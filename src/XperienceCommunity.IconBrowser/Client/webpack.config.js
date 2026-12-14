const kenticoWebpackConfig = require('@kentico/xperience-webpack-config/lib/kentico-xperience-webpack-config');

module.exports = (webpackConfigEnv, argv) => {
    // Kentico's defaults build src/entry.tsx to dist, which is what the project file embeds.
    const baseConfig = kenticoWebpackConfig({
        orgName: 'xperiencecommunity',
        projectName: 'icon-browser',
        argv: argv,
    });

    baseConfig.module = {
        rules: [
            {
                test: /\.(ts|tsx|js|jsx)$/,
                exclude: /node_modules/,
                use: {
                    loader: 'babel-loader',
                    options: {
                        presets: [
                            '@babel/preset-env',
                            '@babel/preset-react',
                            '@babel/preset-typescript'
                        ]
                    }
                }
            }
        ]
    };

    // The entry file's name has a hash in it, and Kentico refuses to start with two of them, so old ones are removed.
    baseConfig.output.clean = true;

    baseConfig.devServer = {
        port: 3009
    };

    return baseConfig;
};
